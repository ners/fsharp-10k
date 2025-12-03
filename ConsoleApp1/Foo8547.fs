namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8547 = Foo of Foo8546 | Bar

[<RequireQualifiedAccess>]
module Foo8547 =
    let foo: Foo8547 = Foo8547.Foo Foo8546.foo
