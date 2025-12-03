namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8803 = Foo of Foo8802 | Bar

[<RequireQualifiedAccess>]
module Foo8803 =
    let foo: Foo8803 = Foo8803.Foo Foo8802.foo
