namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8897 =
    | Foo of Foo8896
    | Bar

[<RequireQualifiedAccess>]
module Foo8897 =
    let foo: Foo8897 = Foo8897.Foo Foo8896.foo

    let tryGetFoo (foo: Foo8897) : Foo8896 option =
        match foo with
        | Foo8897.Foo foo -> Some foo
        | Foo8897.Bar -> None
