namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2705 =
    | Foo of Foo2704
    | Bar

[<RequireQualifiedAccess>]
module Foo2705 =
    let foo: Foo2705 = Foo2705.Foo Foo2704.foo

    let tryGetFoo (foo: Foo2705) : Foo2704 option =
        match foo with
        | Foo2705.Foo foo -> Some foo
        | Foo2705.Bar -> None
