namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8998 =
    | Foo of Foo8997
    | Bar

[<RequireQualifiedAccess>]
module Foo8998 =
    let foo: Foo8998 = Foo8998.Foo Foo8997.foo

    let tryGetFoo (foo: Foo8998) : Foo8997 option =
        match foo with
        | Foo8998.Foo foo -> Some foo
        | Foo8998.Bar -> None
