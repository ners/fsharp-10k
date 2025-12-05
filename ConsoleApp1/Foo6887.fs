namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6887 =
    | Foo of Foo6886
    | Bar

[<RequireQualifiedAccess>]
module Foo6887 =
    let foo: Foo6887 = Foo6887.Foo Foo6886.foo

    let tryGetFoo (foo: Foo6887) : Foo6886 option =
        match foo with
        | Foo6887.Foo foo -> Some foo
        | Foo6887.Bar -> None
