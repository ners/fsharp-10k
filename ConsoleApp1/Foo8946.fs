namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8946 =
    | Foo of Foo8945
    | Bar

[<RequireQualifiedAccess>]
module Foo8946 =
    let foo: Foo8946 = Foo8946.Foo Foo8945.foo

    let tryGetFoo (foo: Foo8946) : Foo8945 option =
        match foo with
        | Foo8946.Foo foo -> Some foo
        | Foo8946.Bar -> None
