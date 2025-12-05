namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8218 =
    | Foo of Foo8217
    | Bar

[<RequireQualifiedAccess>]
module Foo8218 =
    let foo: Foo8218 = Foo8218.Foo Foo8217.foo

    let tryGetFoo (foo: Foo8218) : Foo8217 option =
        match foo with
        | Foo8218.Foo foo -> Some foo
        | Foo8218.Bar -> None
