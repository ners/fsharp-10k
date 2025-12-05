namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo869 =
    | Foo of Foo868
    | Bar

[<RequireQualifiedAccess>]
module Foo869 =
    let foo: Foo869 = Foo869.Foo Foo868.foo

    let tryGetFoo (foo: Foo869) : Foo868 option =
        match foo with
        | Foo869.Foo foo -> Some foo
        | Foo869.Bar -> None
