namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1267 =
    | Foo of Foo1266
    | Bar

[<RequireQualifiedAccess>]
module Foo1267 =
    let foo: Foo1267 = Foo1267.Foo Foo1266.foo

    let tryGetFoo (foo: Foo1267) : Foo1266 option =
        match foo with
        | Foo1267.Foo foo -> Some foo
        | Foo1267.Bar -> None
