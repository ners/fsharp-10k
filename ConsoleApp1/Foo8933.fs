namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8933 =
    | Foo of Foo8932
    | Bar

[<RequireQualifiedAccess>]
module Foo8933 =
    let foo: Foo8933 = Foo8933.Foo Foo8932.foo

    let tryGetFoo (foo: Foo8933) : Foo8932 option =
        match foo with
        | Foo8933.Foo foo -> Some foo
        | Foo8933.Bar -> None
