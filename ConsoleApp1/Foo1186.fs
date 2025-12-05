namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1186 =
    | Foo of Foo1185
    | Bar

[<RequireQualifiedAccess>]
module Foo1186 =
    let foo: Foo1186 = Foo1186.Foo Foo1185.foo

    let tryGetFoo (foo: Foo1186) : Foo1185 option =
        match foo with
        | Foo1186.Foo foo -> Some foo
        | Foo1186.Bar -> None
