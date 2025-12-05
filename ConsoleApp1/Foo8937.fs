namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8937 =
    | Foo of Foo8936
    | Bar

[<RequireQualifiedAccess>]
module Foo8937 =
    let foo: Foo8937 = Foo8937.Foo Foo8936.foo

    let tryGetFoo (foo: Foo8937) : Foo8936 option =
        match foo with
        | Foo8937.Foo foo -> Some foo
        | Foo8937.Bar -> None
