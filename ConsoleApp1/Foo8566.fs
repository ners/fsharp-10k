namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8566 =
    | Foo of Foo8565
    | Bar

[<RequireQualifiedAccess>]
module Foo8566 =
    let foo: Foo8566 = Foo8566.Foo Foo8565.foo

    let tryGetFoo (foo: Foo8566) : Foo8565 option =
        match foo with
        | Foo8566.Foo foo -> Some foo
        | Foo8566.Bar -> None
