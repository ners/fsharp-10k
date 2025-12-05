namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8629 =
    | Foo of Foo8628
    | Bar

[<RequireQualifiedAccess>]
module Foo8629 =
    let foo: Foo8629 = Foo8629.Foo Foo8628.foo

    let tryGetFoo (foo: Foo8629) : Foo8628 option =
        match foo with
        | Foo8629.Foo foo -> Some foo
        | Foo8629.Bar -> None
