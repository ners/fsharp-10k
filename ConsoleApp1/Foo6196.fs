namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6196 =
    | Foo of Foo6195
    | Bar

[<RequireQualifiedAccess>]
module Foo6196 =
    let foo: Foo6196 = Foo6196.Foo Foo6195.foo

    let tryGetFoo (foo: Foo6196) : Foo6195 option =
        match foo with
        | Foo6196.Foo foo -> Some foo
        | Foo6196.Bar -> None
