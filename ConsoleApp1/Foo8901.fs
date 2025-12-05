namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8901 =
    | Foo of Foo8900
    | Bar

[<RequireQualifiedAccess>]
module Foo8901 =
    let foo: Foo8901 = Foo8901.Foo Foo8900.foo

    let tryGetFoo (foo: Foo8901) : Foo8900 option =
        match foo with
        | Foo8901.Foo foo -> Some foo
        | Foo8901.Bar -> None
