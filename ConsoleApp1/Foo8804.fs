namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8804 = Foo of Foo8803 | Bar

[<RequireQualifiedAccess>]
module Foo8804 =
    let foo: Foo8804 = Foo8804.Foo Foo8803.foo
