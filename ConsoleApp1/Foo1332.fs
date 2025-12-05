namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1332 =
    | Foo of Foo1331
    | Bar

[<RequireQualifiedAccess>]
module Foo1332 =
    let foo: Foo1332 = Foo1332.Foo Foo1331.foo

    let tryGetFoo (foo: Foo1332) : Foo1331 option =
        match foo with
        | Foo1332.Foo foo -> Some foo
        | Foo1332.Bar -> None
