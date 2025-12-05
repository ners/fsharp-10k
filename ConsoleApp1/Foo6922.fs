namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6922 =
    | Foo of Foo6921
    | Bar

[<RequireQualifiedAccess>]
module Foo6922 =
    let foo: Foo6922 = Foo6922.Foo Foo6921.foo

    let tryGetFoo (foo: Foo6922) : Foo6921 option =
        match foo with
        | Foo6922.Foo foo -> Some foo
        | Foo6922.Bar -> None
