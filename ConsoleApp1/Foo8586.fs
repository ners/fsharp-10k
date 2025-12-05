namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8586 =
    | Foo of Foo8585
    | Bar

[<RequireQualifiedAccess>]
module Foo8586 =
    let foo: Foo8586 = Foo8586.Foo Foo8585.foo

    let tryGetFoo (foo: Foo8586) : Foo8585 option =
        match foo with
        | Foo8586.Foo foo -> Some foo
        | Foo8586.Bar -> None
