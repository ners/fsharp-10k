namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8296 =
    | Foo of Foo8295
    | Bar

[<RequireQualifiedAccess>]
module Foo8296 =
    let foo: Foo8296 = Foo8296.Foo Foo8295.foo

    let tryGetFoo (foo: Foo8296) : Foo8295 option =
        match foo with
        | Foo8296.Foo foo -> Some foo
        | Foo8296.Bar -> None
