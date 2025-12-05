namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8853 =
    | Foo of Foo8852
    | Bar

[<RequireQualifiedAccess>]
module Foo8853 =
    let foo: Foo8853 = Foo8853.Foo Foo8852.foo

    let tryGetFoo (foo: Foo8853) : Foo8852 option =
        match foo with
        | Foo8853.Foo foo -> Some foo
        | Foo8853.Bar -> None
