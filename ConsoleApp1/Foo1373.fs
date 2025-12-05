namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1373 =
    | Foo of Foo1372
    | Bar

[<RequireQualifiedAccess>]
module Foo1373 =
    let foo: Foo1373 = Foo1373.Foo Foo1372.foo

    let tryGetFoo (foo: Foo1373) : Foo1372 option =
        match foo with
        | Foo1373.Foo foo -> Some foo
        | Foo1373.Bar -> None
