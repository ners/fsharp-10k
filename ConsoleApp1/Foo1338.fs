namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1338 =
    | Foo of Foo1337
    | Bar

[<RequireQualifiedAccess>]
module Foo1338 =
    let foo: Foo1338 = Foo1338.Foo Foo1337.foo

    let tryGetFoo (foo: Foo1338) : Foo1337 option =
        match foo with
        | Foo1338.Foo foo -> Some foo
        | Foo1338.Bar -> None
