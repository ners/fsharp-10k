namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6188 =
    | Foo of Foo6187
    | Bar

[<RequireQualifiedAccess>]
module Foo6188 =
    let foo: Foo6188 = Foo6188.Foo Foo6187.foo

    let tryGetFoo (foo: Foo6188) : Foo6187 option =
        match foo with
        | Foo6188.Foo foo -> Some foo
        | Foo6188.Bar -> None
