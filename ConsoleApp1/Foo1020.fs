namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1020 =
    | Foo of Foo1019
    | Bar

[<RequireQualifiedAccess>]
module Foo1020 =
    let foo: Foo1020 = Foo1020.Foo Foo1019.foo

    let tryGetFoo (foo: Foo1020) : Foo1019 option =
        match foo with
        | Foo1020.Foo foo -> Some foo
        | Foo1020.Bar -> None
