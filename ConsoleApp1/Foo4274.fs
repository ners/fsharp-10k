namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4274 =
    | Foo of Foo4273
    | Bar

[<RequireQualifiedAccess>]
module Foo4274 =
    let foo: Foo4274 = Foo4274.Foo Foo4273.foo

    let tryGetFoo (foo: Foo4274) : Foo4273 option =
        match foo with
        | Foo4274.Foo foo -> Some foo
        | Foo4274.Bar -> None
