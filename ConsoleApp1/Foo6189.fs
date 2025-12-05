namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6189 =
    | Foo of Foo6188
    | Bar

[<RequireQualifiedAccess>]
module Foo6189 =
    let foo: Foo6189 = Foo6189.Foo Foo6188.foo

    let tryGetFoo (foo: Foo6189) : Foo6188 option =
        match foo with
        | Foo6189.Foo foo -> Some foo
        | Foo6189.Bar -> None
