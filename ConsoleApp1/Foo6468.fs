namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6468 =
    | Foo of Foo6467
    | Bar

[<RequireQualifiedAccess>]
module Foo6468 =
    let foo: Foo6468 = Foo6468.Foo Foo6467.foo

    let tryGetFoo (foo: Foo6468) : Foo6467 option =
        match foo with
        | Foo6468.Foo foo -> Some foo
        | Foo6468.Bar -> None
