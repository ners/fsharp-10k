namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo35 =
    | Foo of Foo34
    | Bar

[<RequireQualifiedAccess>]
module Foo35 =
    let foo: Foo35 = Foo35.Foo Foo34.foo

    let tryGetFoo (foo: Foo35) : Foo34 option =
        match foo with
        | Foo35.Foo foo -> Some foo
        | Foo35.Bar -> None
