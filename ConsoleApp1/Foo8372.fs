namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8372 =
    | Foo of Foo8371
    | Bar

[<RequireQualifiedAccess>]
module Foo8372 =
    let foo: Foo8372 = Foo8372.Foo Foo8371.foo

    let tryGetFoo (foo: Foo8372) : Foo8371 option =
        match foo with
        | Foo8372.Foo foo -> Some foo
        | Foo8372.Bar -> None
