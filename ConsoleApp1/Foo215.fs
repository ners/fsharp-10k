namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo215 =
    | Foo of Foo214
    | Bar

[<RequireQualifiedAccess>]
module Foo215 =
    let foo: Foo215 = Foo215.Foo Foo214.foo

    let tryGetFoo (foo: Foo215) : Foo214 option =
        match foo with
        | Foo215.Foo foo -> Some foo
        | Foo215.Bar -> None
