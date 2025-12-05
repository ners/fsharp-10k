namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8896 =
    | Foo of Foo8895
    | Bar

[<RequireQualifiedAccess>]
module Foo8896 =
    let foo: Foo8896 = Foo8896.Foo Foo8895.foo

    let tryGetFoo (foo: Foo8896) : Foo8895 option =
        match foo with
        | Foo8896.Foo foo -> Some foo
        | Foo8896.Bar -> None
