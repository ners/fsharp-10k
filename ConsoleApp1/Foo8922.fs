namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8922 =
    | Foo of Foo8921
    | Bar

[<RequireQualifiedAccess>]
module Foo8922 =
    let foo: Foo8922 = Foo8922.Foo Foo8921.foo

    let tryGetFoo (foo: Foo8922) : Foo8921 option =
        match foo with
        | Foo8922.Foo foo -> Some foo
        | Foo8922.Bar -> None
