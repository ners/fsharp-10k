namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8539 =
    | Foo of Foo8538
    | Bar

[<RequireQualifiedAccess>]
module Foo8539 =
    let foo: Foo8539 = Foo8539.Foo Foo8538.foo

    let tryGetFoo (foo: Foo8539) : Foo8538 option =
        match foo with
        | Foo8539.Foo foo -> Some foo
        | Foo8539.Bar -> None
