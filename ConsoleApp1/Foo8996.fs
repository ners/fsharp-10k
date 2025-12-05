namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8996 =
    | Foo of Foo8995
    | Bar

[<RequireQualifiedAccess>]
module Foo8996 =
    let foo: Foo8996 = Foo8996.Foo Foo8995.foo

    let tryGetFoo (foo: Foo8996) : Foo8995 option =
        match foo with
        | Foo8996.Foo foo -> Some foo
        | Foo8996.Bar -> None
