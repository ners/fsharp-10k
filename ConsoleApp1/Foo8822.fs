namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8822 = Foo of Foo8821 | Bar

[<RequireQualifiedAccess>]
module Foo8822 =
    let foo: Foo8822 = Foo8822.Foo Foo8821.foo
