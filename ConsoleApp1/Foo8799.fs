namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8799 =
    | Foo of Foo8798
    | Bar

[<RequireQualifiedAccess>]
module Foo8799 =
    let foo: Foo8799 = Foo8799.Foo Foo8798.foo

    let tryGetFoo (foo: Foo8799) : Foo8798 option =
        match foo with
        | Foo8799.Foo foo -> Some foo
        | Foo8799.Bar -> None
