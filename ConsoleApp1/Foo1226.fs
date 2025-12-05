namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1226 =
    | Foo of Foo1225
    | Bar

[<RequireQualifiedAccess>]
module Foo1226 =
    let foo: Foo1226 = Foo1226.Foo Foo1225.foo

    let tryGetFoo (foo: Foo1226) : Foo1225 option =
        match foo with
        | Foo1226.Foo foo -> Some foo
        | Foo1226.Bar -> None
