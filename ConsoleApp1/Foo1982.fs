namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1982 =
    | Foo of Foo1981
    | Bar

[<RequireQualifiedAccess>]
module Foo1982 =
    let foo: Foo1982 = Foo1982.Foo Foo1981.foo

    let tryGetFoo (foo: Foo1982) : Foo1981 option =
        match foo with
        | Foo1982.Foo foo -> Some foo
        | Foo1982.Bar -> None
