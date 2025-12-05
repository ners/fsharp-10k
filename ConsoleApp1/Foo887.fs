namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo887 =
    | Foo of Foo886
    | Bar

[<RequireQualifiedAccess>]
module Foo887 =
    let foo: Foo887 = Foo887.Foo Foo886.foo

    let tryGetFoo (foo: Foo887) : Foo886 option =
        match foo with
        | Foo887.Foo foo -> Some foo
        | Foo887.Bar -> None
