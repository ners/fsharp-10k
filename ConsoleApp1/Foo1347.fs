namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1347 =
    | Foo of Foo1346
    | Bar

[<RequireQualifiedAccess>]
module Foo1347 =
    let foo: Foo1347 = Foo1347.Foo Foo1346.foo

    let tryGetFoo (foo: Foo1347) : Foo1346 option =
        match foo with
        | Foo1347.Foo foo -> Some foo
        | Foo1347.Bar -> None
