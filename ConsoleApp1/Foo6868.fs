namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6868 =
    | Foo of Foo6867
    | Bar

[<RequireQualifiedAccess>]
module Foo6868 =
    let foo: Foo6868 = Foo6868.Foo Foo6867.foo

    let tryGetFoo (foo: Foo6868) : Foo6867 option =
        match foo with
        | Foo6868.Foo foo -> Some foo
        | Foo6868.Bar -> None
