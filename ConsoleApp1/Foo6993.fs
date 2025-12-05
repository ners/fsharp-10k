namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6993 =
    | Foo of Foo6992
    | Bar

[<RequireQualifiedAccess>]
module Foo6993 =
    let foo: Foo6993 = Foo6993.Foo Foo6992.foo

    let tryGetFoo (foo: Foo6993) : Foo6992 option =
        match foo with
        | Foo6993.Foo foo -> Some foo
        | Foo6993.Bar -> None
