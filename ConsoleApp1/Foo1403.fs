namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1403 =
    | Foo of Foo1402
    | Bar

[<RequireQualifiedAccess>]
module Foo1403 =
    let foo: Foo1403 = Foo1403.Foo Foo1402.foo

    let tryGetFoo (foo: Foo1403) : Foo1402 option =
        match foo with
        | Foo1403.Foo foo -> Some foo
        | Foo1403.Bar -> None
