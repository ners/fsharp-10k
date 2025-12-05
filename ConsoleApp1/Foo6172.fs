namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6172 =
    | Foo of Foo6171
    | Bar

[<RequireQualifiedAccess>]
module Foo6172 =
    let foo: Foo6172 = Foo6172.Foo Foo6171.foo

    let tryGetFoo (foo: Foo6172) : Foo6171 option =
        match foo with
        | Foo6172.Foo foo -> Some foo
        | Foo6172.Bar -> None
