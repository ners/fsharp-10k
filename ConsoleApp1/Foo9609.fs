namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9609 = Foo of Foo9608 | Bar

[<RequireQualifiedAccess>]
module Foo9609 =
    let foo: Foo9609 = Foo9609.Foo Foo9608.foo
