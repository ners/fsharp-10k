namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2523 =
    | Foo of Foo2522
    | Bar

[<RequireQualifiedAccess>]
module Foo2523 =
    let foo: Foo2523 = Foo2523.Foo Foo2522.foo

    let tryGetFoo (foo: Foo2523) : Foo2522 option =
        match foo with
        | Foo2523.Foo foo -> Some foo
        | Foo2523.Bar -> None
