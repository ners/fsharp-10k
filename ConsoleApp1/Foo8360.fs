namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8360 =
    | Foo of Foo8359
    | Bar

[<RequireQualifiedAccess>]
module Foo8360 =
    let foo: Foo8360 = Foo8360.Foo Foo8359.foo

    let tryGetFoo (foo: Foo8360) : Foo8359 option =
        match foo with
        | Foo8360.Foo foo -> Some foo
        | Foo8360.Bar -> None
