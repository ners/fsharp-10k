namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1329 =
    | Foo of Foo1328
    | Bar

[<RequireQualifiedAccess>]
module Foo1329 =
    let foo: Foo1329 = Foo1329.Foo Foo1328.foo

    let tryGetFoo (foo: Foo1329) : Foo1328 option =
        match foo with
        | Foo1329.Foo foo -> Some foo
        | Foo1329.Bar -> None
