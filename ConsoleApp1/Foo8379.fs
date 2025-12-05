namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8379 =
    | Foo of Foo8378
    | Bar

[<RequireQualifiedAccess>]
module Foo8379 =
    let foo: Foo8379 = Foo8379.Foo Foo8378.foo

    let tryGetFoo (foo: Foo8379) : Foo8378 option =
        match foo with
        | Foo8379.Foo foo -> Some foo
        | Foo8379.Bar -> None
