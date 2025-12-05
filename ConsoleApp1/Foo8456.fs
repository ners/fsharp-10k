namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8456 =
    | Foo of Foo8455
    | Bar

[<RequireQualifiedAccess>]
module Foo8456 =
    let foo: Foo8456 = Foo8456.Foo Foo8455.foo

    let tryGetFoo (foo: Foo8456) : Foo8455 option =
        match foo with
        | Foo8456.Foo foo -> Some foo
        | Foo8456.Bar -> None
