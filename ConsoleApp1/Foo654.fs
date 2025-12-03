namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo654 = Foo of Foo653 | Bar

[<RequireQualifiedAccess>]
module Foo654 =
    let foo: Foo654 = Foo654.Foo Foo653.foo
