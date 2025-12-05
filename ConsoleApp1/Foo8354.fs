namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8354 =
    | Foo of Foo8353
    | Bar

[<RequireQualifiedAccess>]
module Foo8354 =
    let foo: Foo8354 = Foo8354.Foo Foo8353.foo

    let tryGetFoo (foo: Foo8354) : Foo8353 option =
        match foo with
        | Foo8354.Foo foo -> Some foo
        | Foo8354.Bar -> None
