namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1276 =
    | Foo of Foo1275
    | Bar

[<RequireQualifiedAccess>]
module Foo1276 =
    let foo: Foo1276 = Foo1276.Foo Foo1275.foo

    let tryGetFoo (foo: Foo1276) : Foo1275 option =
        match foo with
        | Foo1276.Foo foo -> Some foo
        | Foo1276.Bar -> None
