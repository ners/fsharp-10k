namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8651 =
    | Foo of Foo8650
    | Bar

[<RequireQualifiedAccess>]
module Foo8651 =
    let foo: Foo8651 = Foo8651.Foo Foo8650.foo

    let tryGetFoo (foo: Foo8651) : Foo8650 option =
        match foo with
        | Foo8651.Foo foo -> Some foo
        | Foo8651.Bar -> None
