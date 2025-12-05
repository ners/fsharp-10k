namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8932 =
    | Foo of Foo8931
    | Bar

[<RequireQualifiedAccess>]
module Foo8932 =
    let foo: Foo8932 = Foo8932.Foo Foo8931.foo

    let tryGetFoo (foo: Foo8932) : Foo8931 option =
        match foo with
        | Foo8932.Foo foo -> Some foo
        | Foo8932.Bar -> None
