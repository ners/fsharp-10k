namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4539 =
    | Foo of Foo4538
    | Bar

[<RequireQualifiedAccess>]
module Foo4539 =
    let foo: Foo4539 = Foo4539.Foo Foo4538.foo

    let tryGetFoo (foo: Foo4539) : Foo4538 option =
        match foo with
        | Foo4539.Foo foo -> Some foo
        | Foo4539.Bar -> None
