namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6166 =
    | Foo of Foo6165
    | Bar

[<RequireQualifiedAccess>]
module Foo6166 =
    let foo: Foo6166 = Foo6166.Foo Foo6165.foo

    let tryGetFoo (foo: Foo6166) : Foo6165 option =
        match foo with
        | Foo6166.Foo foo -> Some foo
        | Foo6166.Bar -> None
