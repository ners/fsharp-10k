namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8728 = Foo of Foo8727 | Bar

[<RequireQualifiedAccess>]
module Foo8728 =
    let foo: Foo8728 = Foo8728.Foo Foo8727.foo
