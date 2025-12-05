namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6782 =
    | Foo of Foo6781
    | Bar

[<RequireQualifiedAccess>]
module Foo6782 =
    let foo: Foo6782 = Foo6782.Foo Foo6781.foo

    let tryGetFoo (foo: Foo6782) : Foo6781 option =
        match foo with
        | Foo6782.Foo foo -> Some foo
        | Foo6782.Bar -> None
