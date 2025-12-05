namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8884 =
    | Foo of Foo8883
    | Bar

[<RequireQualifiedAccess>]
module Foo8884 =
    let foo: Foo8884 = Foo8884.Foo Foo8883.foo

    let tryGetFoo (foo: Foo8884) : Foo8883 option =
        match foo with
        | Foo8884.Foo foo -> Some foo
        | Foo8884.Bar -> None
